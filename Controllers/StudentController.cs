using Microsoft.AspNetCore.Mvc;
using System.Text;

public class StudentController : Controller
{
    // SAMPLE IN-MEMORY DB FOR WORKSHOP
    private static List<Student> students = new List<Student>()
    {
        new Student{ Id=1, FullName="Raghu S", Email="raghu@example.com", Course="CSE", City="Bengaluru", Phone="9999999999", FeePaid=25000, AdmissionDate=DateTime.Today.AddMonths(-2)},
        new Student{ Id=2, FullName="Sahana R", Email="sahana@example.com", Course="ECE", City="Mysuru", Phone="8888888888", FeePaid=23000, AdmissionDate=DateTime.Today.AddMonths(-1)},
        new Student{ Id=3, FullName="Arun K", Email="arun@example.com", Course="ISE", City="Udupi", Phone="7777777777", FeePaid=30000, AdmissionDate=DateTime.Today.AddMonths(-6)}
    };

    const int PageSize = 10;

    // -----------------------------------------
    // Dashboard + Search + Pagination
    // -----------------------------------------
    public IActionResult Index(string search, int page = 1)
    {
        var query = students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string s = search.ToLower();
            query = query.Where(x =>
                x.FullName.ToLower().Contains(s) ||
                x.Email.ToLower().Contains(s) ||
                x.Course.ToLower().Contains(s) ||
                x.City.ToLower().Contains(s)
            );
        }

        int total = query.Count();
        var pageList = query.OrderByDescending(x => x.AdmissionDate)
                            .Skip((page - 1) * PageSize)
                            .Take(PageSize)
                            .ToList();

        ViewBag.Search = search ?? "";
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)PageSize);
        ViewBag.IsAdmin = AccountController.IsAdmin(HttpContext);

        return View(pageList);
    }

    // -----------------------------------------
    // Add Student
    // -----------------------------------------
    [HttpGet]
    public IActionResult Add()
    {
        if (!AccountController.IsAdmin(HttpContext))
            return RedirectToAction("Login", "Account", new { returnUrl = "/Student/Add" });

        return View(new Student { AdmissionDate = DateTime.Today });
    }

    [HttpPost]
    public IActionResult Add(Student s)
    {
        if (!AccountController.IsAdmin(HttpContext))
            return RedirectToAction("Login", "Account");

        s.Id = students.Any() ? students.Max(x => x.Id) + 1 : 1;
        students.Add(s);

        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------
    // Edit Student
    // -----------------------------------------
    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (!AccountController.IsAdmin(HttpContext))
            return RedirectToAction("Login", "Account", new { returnUrl = $"/Student/Edit/{id}" });

        var st = students.FirstOrDefault(x => x.Id == id);
        if (st == null) return NotFound();

        return View(st);
    }

    [HttpPost]
    public IActionResult Edit(Student s)
    {
        if (!AccountController.IsAdmin(HttpContext))
            return RedirectToAction("Login", "Account");

        var old = students.FirstOrDefault(x => x.Id == s.Id);
        if (old == null) return NotFound();

        old.FullName = s.FullName;
        old.Email = s.Email;
        old.Course = s.Course;
        old.City = s.City;
        old.Phone = s.Phone;
        old.FeePaid = s.FeePaid;
        old.AdmissionDate = s.AdmissionDate;

        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------
    // Details (Profile View)
    // -----------------------------------------
    public IActionResult Details(int id)
    {
        var st = students.FirstOrDefault(x => x.Id == id);
        if (st == null) return NotFound();

        ViewBag.IsAdmin = AccountController.IsAdmin(HttpContext);
        return View(st);
    }

    // -----------------------------------------
    // Delete
    // -----------------------------------------
    [HttpPost]
    public IActionResult Delete(int id)
    {
        if (!AccountController.IsAdmin(HttpContext))
            return RedirectToAction("Login", "Account");

        students.RemoveAll(x => x.Id == id);
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------
    // CSV EXPORT
    // -----------------------------------------
    public IActionResult ExportCsv(string search)
    {
        var query = students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(x =>
                x.FullName.ToLower().Contains(s) ||
                x.Email.ToLower().Contains(s)
            );
        }

        var list = query.ToList();
        var sb = new StringBuilder();
        sb.AppendLine("Id,FullName,Email,Course,Phone,City,AdmissionDate,FeePaid");

        foreach (var st in list)
        {
            sb.AppendLine($"{st.Id},\"{st.FullName}\",\"{st.Email}\",\"{st.Course}\",\"{st.Phone}\",\"{st.City}\",{st.AdmissionDate:yyyy-MM-dd},{st.FeePaid}");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "students.csv");
    }

    // -----------------------------------------
    // Chart.js Data API
    // -----------------------------------------
    public IActionResult ChartData()
    {
        var data = students
            .GroupBy(s => s.Course)
            .Select(g => new
            {
                course = g.Key,
                count = g.Count(),
                totalFee = g.Sum(x => x.FeePaid)
            })
            .ToList();

        return Json(data);
    }
}
