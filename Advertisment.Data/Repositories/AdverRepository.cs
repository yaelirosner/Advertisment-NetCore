using Advertisment.Core.Entities;
using Advertisment.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advertisment.Data.Repositories
{
    //לעשות על כל המאגרי נתונים ToList()
    public class AdverRepository : IAdverRepository
    {
        private readonly DataContext _context;
        public AdverRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<List<Adver>> GetAllAsync()
        {
            return await _context.advers.ToListAsync();
        }

        public async Task<Adver> GetByIdAsync(int id)
        {
            return await _context.advers.FirstOrDefaultAsync(a => a.id == id);
        }
        public async Task<Adver> AddAdverAsync(Adver adver)
        {
           await _context.advers.AddAsync(adver);
            await SaveAsync();
            return adver;
        }
        public async Task<int> GetByIndexAsync(int id)
        {
            var list = await _context.advers.ToListAsync();
            return list.FindIndex(a => a.id == id);
        }


        public async Task<Adver> UpdateAdverAsync(int id, Adver adver)
        {
            // 1. שליפת האובייקט הקיים מהדאטה-בייס (כדי להבטיח שהוא תחת מעקב של ה-Context)
            var a = await GetByIdAsync(id);

            if (a == null)
            {
                return null; // או לזרוק שגיאה
            }

            // 2. עדכון השדות ידנית
            a.desc = adver.desc;
            a.date = adver.date;
            a.start = adver.start;
            a.end = adver.end;
            a.sumLikes = adver.sumLikes;
            // אם יש עוד שדות, תוסיף אותם כאן

            // 3. שמירה
            await SaveAsync();
            return a;
        }
        public async Task SaveAsync()
        {
           await _context.SaveChangesAsync();
        }
    }
}

