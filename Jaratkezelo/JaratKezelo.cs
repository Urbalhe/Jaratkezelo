using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using System.Diagnostics;


namespace JaratKezeloProject
{
	public class JaratKezelo
	{
		private List<Jarat> jaratok = new List<Jarat>();

		
		public void UjJarat(string jaratSzam, string honnan, string hova, DateTime indulas)
		{
			if (jaratok.Any(j => j.JaratSzam == jaratSzam))
				throw new ArgumentException("Ilyen járat már létezik!");

			jaratok.Add(new Jarat(jaratSzam, honnan, hova, indulas));
		}

		public void Keses(string jaratSzam, int kesesPerc)
		{
			if (kesesPerc < 0)
				throw new ArgumentException("A késés nem lehet negatív!");

			var jarat = jaratok.FirstOrDefault(j => j.JaratSzam == jaratSzam);
			if (jarat == null)
				throw new ArgumentException("Nincs ilyen járat!");

			jarat.Indulas = jarat.Indulas.AddMinutes(kesesPerc);
		}

		
		public DateTime MikorIndul(string jaratSzam)
		{
			var jarat = jaratok.FirstOrDefault(j => j.JaratSzam == jaratSzam);
			if (jarat == null)
				throw new ArgumentException("Nincs ilyen járat!");

			return jarat.Indulas;
		}

		
		public List<Jarat> JaratokIndulasiHelyrol(string repter)
		{
			return jaratok.Where(j => j.RepterHonnan == repter).ToList();
		}
	}
}
