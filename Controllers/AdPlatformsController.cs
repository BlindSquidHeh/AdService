using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdService.Controllers
{
    public class Node
    {
        public List<string> Platforms { get; } = new List<string>();
        public Dictionary<string, Node> Children { get; } = new Dictionary<string, Node>(StringComparer.OrdinalIgnoreCase);
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AdPlatformsController : ControllerBase
    {
        private static Node _root = new Node();

        // Загружает рекламные площадки из содержимого файла, перезаписывая существующие данные
        [HttpPost("load")]
        public IActionResult Load([FromBody] string fileContent)
        {
            if (fileContent == null) return BadRequest("Содержимое файла обязательно.");

            var newRoot = new Node();
            var lines = fileContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                var parts = trimmed.Split(':', 2);
                if (parts.Length < 2) continue;

                var name = parts[0].Trim();
                if (string.IsNullOrEmpty(name)) continue;

                var locsStr = parts[1].Trim();
                var locs = locsStr.Split(',').Select(l => l.Trim()).Where(l => !string.IsNullOrEmpty(l));

                foreach (var loc in locs)
                {
                    var segments = NormalizeLocation(loc);
                    if (segments == null) continue;

                    Node current = newRoot;
                    foreach (var seg in segments)
                    {
                        if (string.IsNullOrEmpty(seg)) continue;

                        if (!current.Children.TryGetValue(seg, out var child))
                        {
                            child = new Node();
                            current.Children[seg] = child;
                        }
                        current = child;
                    }
                    current.Platforms.Add(name);
                }
            }

            _root = newRoot;
            return Ok();
        }

        // Возвращает список рекламных площадок для заданной локации
        [HttpGet]
        public IActionResult Get([FromQuery] string location)
        {
            if (string.IsNullOrEmpty(location)) return BadRequest("Локация обязательна.");

            var segments = NormalizeLocation(location);
            if (segments == null) return BadRequest("Неверный формат локации.");

            List<string> result = new List<string>();
            Node current = _root;

            result.AddRange(current.Platforms);

            foreach (var seg in segments)
            {
                if (string.IsNullOrEmpty(seg)) break;

                if (!current.Children.TryGetValue(seg, out var child)) break;

                current = child;
                result.AddRange(current.Platforms);
            }

            var unique = result.Distinct().ToList();
            unique.Sort();

            return Ok(unique);
        }

        private string[] NormalizeLocation(string loc)
        {
            if (string.IsNullOrEmpty(loc) || !loc.StartsWith("/")) return null;

            loc = loc.TrimEnd('/');
            var path = loc.Substring(1);
            if (string.IsNullOrEmpty(path)) return new string[0];

            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Any(string.IsNullOrEmpty)) return null;

            return segments;
        }
    }
}