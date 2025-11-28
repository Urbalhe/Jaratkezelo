using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using System.Diagnostics;


namespace JaratKezeloProject
{
	public class Jarat
	{
		public string JaratSzam { get; set; }
		public string RepterHonnan { get; set; }
		public string RepterHova { get; set; }
		public DateTime Indulas { get; set; }

		public Jarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas)
		{
			JaratSzam = jaratSzam;
			RepterHonnan = repterHonnan;
			RepterHova = repterHova;
			Indulas = indulas;
		}
	}
}
