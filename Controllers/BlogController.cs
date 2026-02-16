using ClockProj.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClockProj.Controllers
{
    public class BlogController : Controller
    {
        // Simple in-memory posts for demo purposes
        private static readonly List<BlogPost> _posts = new()
        {
            new BlogPost
            {
                Id = 1,
                Slug = "welcome-to-clockproj",
                Title = "Welcome to the ClockProj blog",
                Summary = "A quick tour of what this small demo app can do and how the time tools are useful in everyday scenarios.",
                Content = @"ClockProj started as a simple experiment: combine a few practical time tools in one clean interface.

On the main dashboard you can see the current time in three time zones side by side. This makes it easier to line up calls across Pakistan, Canada and the US without opening multiple tabs or guessing offsets.

The stopwatch is intentionally lightweight. It runs entirely in your browser and is designed for quick tasks such as timing a coding kata, a coffee break or short study sessions.

Because this is only a demo, everything is kept intentionally simple: ASP.NET Core MVC, Bootstrap, and a couple of controller actions. That also makes it a nice starting point if you want to extend it with your own ideas.",
                PublishedAt = DateTime.UtcNow.AddDays(-2),
                Author = "Demo Author",
                Category = "Announcements"
            },
            new BlogPost
            {
                Id = 2,
                Slug = "three-ways-to-use-time-zones",
                Title = "3 practical ways to use the world time view",
                Summary = "Ideas for how the world time view can help with scheduling, focus and collaboration across multiple time zones.",
                Content = @"The world time view in ClockProj is small, but surprisingly helpful if you work with people in different regions.

1. Planning meetings: instead of asking ""what time is it there?"", keep this tab open and glance at the current time for each region.
2. Working in focus blocks: pick a city as your ""anchor"" time zone and align your deep-work blocks with a teammate's working hours.
3. Avoiding late-night messages: before you send that message, quickly check whether it is already the middle of the night for someone on your team.",
                PublishedAt = DateTime.UtcNow.AddDays(-1),
                Author = "Demo Author",
                Category = "Guides"
            },
            new BlogPost
            {
                Id = 3,
                Slug = "simple-stopwatch-habits",
                Title = "Simple habits you can track with the stopwatch",
                Summary = "The stopwatch is minimal on purpose. Here are a few habits you can time with it every day.",
                Content = @"Because the stopwatch runs entirely in the browser, it is perfect for small, low-friction habits.

Here are a few ideas:
- 25 minute focus sessions (Pomodoro style)
- Short breaks away from your desk
- Quick daily stretching or walk

You don't need accounts or dashboards here—just a clean timer you can start, stop and reset in a couple of clicks.",
                PublishedAt = DateTime.UtcNow,
                Author = "Demo Author",
                Category = "Productivity"
            }
        };

        public IActionResult Index()
        {
            // Newest first
            var posts = _posts
                .OrderByDescending(p => p.PublishedAt)
                .ToList();

            return View(posts);
        }

        [Route("blog/{slug}")]
        public IActionResult Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return RedirectToAction(nameof(Index));
            }

            var post = _posts.FirstOrDefault(p => p.Slug == slug);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }
    }
}

