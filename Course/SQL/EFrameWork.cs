using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL
{
    internal class EFrameWork
    {
        public EFrameWork() { }
        public void Show()
        {
            using (ContextManager context = new ContextManager())
            {
                foreach (var item in context.Participants.ToList())
                {
                    Console.WriteLine(item.FIO);
                }


                var items = context.Results
                .Where(r => r.PrizePlace == true)
                .GroupBy(r => r.Participant.FIO)
                .Select(g => new
                {
                    FIO = g.Key,
                    Total = g.Max(r => r.TotalPoints)
                })
                .OrderByDescending(x => x.Total)
                .ThenBy(x => x.FIO);


                foreach (var item in items)
                {
                    Console.WriteLine($"{item.FIO} {item.Total}");
                }




                var trailItems = context.Trails
                    .Where(t => t.TrailDistance > 2 && t.TrailDistance < 2.5)
                    .ToList();
                foreach (var item in trailItems)
                {
                    item.TrailDifficulty = "желтый";
                }
                context.SaveChanges();


                var trackItmes = context.Trails
                    .Where(t => !context.Tracks.Any(tr => tr.TrailID == t.TrailID))
                    .ExecuteDelete();
            }


        }
    }
}
