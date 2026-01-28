using System;
using System.Collections.Generic;
using System.Linq;

namespace MauiApp6.Services
{
    public class JournalEntry
    {
        public string Id { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Text { get; set; } = string.Empty;
        public string PrimaryMood { get; set; } = string.Empty;
        public List<string> SecondaryMoods { get; set; } = new List<string>();
        public List<string> Tags { get; set; } = new List<string>();
    }

    public class JournalService
    {
        private List<JournalEntry> _entries = new List<JournalEntry>();

        public void AddEntry(JournalEntry entry)
        {
            if (entry.Id == string.Empty)
            {
                entry.Id = Guid.NewGuid().ToString();
            }
            _entries.Insert(0, entry);
        }

        public void UpdateEntry(JournalEntry entry)
        {
            var existing = _entries.FirstOrDefault(e => e.Id == entry.Id);
            if (existing != null)
            {
                var index = _entries.IndexOf(existing);
                _entries[index] = entry;
            }
        }

        public void DeleteEntry(string id)
        {
            var entry = _entries.FirstOrDefault(e => e.Id == id);
            if (entry != null)
            {
                _entries.Remove(entry);
            }
        }

        public JournalEntry GetEntry(string id)
        {
            return _entries.FirstOrDefault(e => e.Id == id) ?? new JournalEntry();
        }

        public List<JournalEntry> GetAllEntries()
        {
            return _entries.OrderByDescending(e => e.Date).ToList();
        }

        public int GetTotalEntries()
        {
            return _entries.Count;
        }

        public int GetEntriesThisMonth()
        {
            var now = DateTime.Now;
            return _entries.Count(e => e.Date.Year == now.Year && e.Date.Month == now.Month);
        }

        public Dictionary<string, int> GetMoodDistribution()
        {
            var distribution = new Dictionary<string, int>
            {
                { "Happy", 0 },
                { "Sad", 0 },
                { "Calm", 0 },
                { "Excited", 0 },
                { "Anxious", 0 },
                { "Neutral", 0 }
            };

            foreach (var entry in _entries)
            {
                if (!string.IsNullOrEmpty(entry.PrimaryMood) && distribution.ContainsKey(entry.PrimaryMood))
                {
                    distribution[entry.PrimaryMood]++;
                }
            }

            return distribution;
        }

        public Dictionary<string, int> GetTagFrequency()
        {
            var tagFreq = new Dictionary<string, int>();
            
            foreach (var entry in _entries)
            {
                foreach (var tag in entry.Tags)
                {
                    if (tagFreq.ContainsKey(tag))
                    {
                        tagFreq[tag]++;
                    }
                    else
                    {
                        tagFreq[tag] = 1;
                    }
                }
            }

            return tagFreq.OrderByDescending(x => x.Value).Take(4).ToDictionary(x => x.Key, x => x.Value);
        }

        public int GetCurrentStreak()
        {
            if (_entries.Count == 0) return 0;

            var today = DateTime.Now.Date;
            int streak = 0;
            var currentDate = today;

            foreach (var entry in _entries.OrderByDescending(e => e.Date.Date).GroupBy(e => e.Date.Date))
            {
                if (entry.Key == currentDate)
                {
                    streak++;
                    currentDate = currentDate.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            return streak;
        }
    }
}
