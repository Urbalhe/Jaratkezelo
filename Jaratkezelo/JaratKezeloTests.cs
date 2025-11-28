using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework; 

namespace JaratKezeloProject.Tests
{
	public class JaratKezeloTests
	{
		private JaratKezelo jk;

		[SetUp]
		public void Setup()
		{
			jk = new JaratKezelo();
		}

		[Test]
		public void UjJarat_HelyesenHozzaad()
		{
			jk.UjJarat("W6-123", "BUD", "LTN", new DateTime(2025, 3, 10, 10, 0, 0));

			var lista = jk.JaratokIndulasiHelyrol("BUD");

			Assert.That(lista.Count, Is.EqualTo(1));
			Assert.That(lista[0].JaratSzam, Is.EqualTo("W6-123"));
		}

		[Test]
		public void UjJarat_DuplumDobKivetelt()
		{
			jk.UjJarat("W6-123", "BUD", "LTN", DateTime.Now);

			Assert.That(() =>
				jk.UjJarat("W6-123", "BUD", "LTN", DateTime.Now),
				Throws.TypeOf<ArgumentException>()
			);
		}

		[Test]
		public void Keses_HozzaadjaAKesest()
		{
			jk.UjJarat("W6-123", "BUD", "LTN", new DateTime(2025, 3, 10, 10, 0, 0));

			jk.Keses("W6-123", 30);

			Assert.That(jk.MikorIndul("W6-123"), Is.EqualTo(new DateTime(2025, 3, 10, 10, 30, 0)));
		}

		[Test]
		public void Keses_NegativKesesDobKivetelt()
		{
			jk.UjJarat("W6-123", "BUD", "LTN", DateTime.Now);

			Assert.That(() => jk.Keses("W6-123", -10),
						Throws.TypeOf<ArgumentException>());
		}

		[Test]
		public void MikorIndul_LetezoJaratotVisszaad()
		{
			jk.UjJarat("W6-123", "BUD", "LTN", new DateTime(2025, 5, 1, 12, 0, 0));

			var ido = jk.MikorIndul("W6-123");

			Assert.That(ido, Is.EqualTo(new DateTime(2025, 5, 1, 12, 0, 0)));
		}

		[Test]
		public void MikorIndul_NemLetezoJaratKivetel()
		{
			Assert.That(() => jk.MikorIndul("AAAAA"),
						Throws.TypeOf<ArgumentException>());
		}

		[Test]
		public void JaratokIndulasiHelyrol_HelyesSzures()
		{
			jk.UjJarat("1", "BUD", "LHR", DateTime.Now);
			jk.UjJarat("2", "BUD", "CDG", DateTime.Now);
			jk.UjJarat("3", "VIE", "FRA", DateTime.Now);

			var budJaratok = jk.JaratokIndulasiHelyrol("BUD");

			Assert.That(budJaratok.Count, Is.EqualTo(2));
			Assert.That(budJaratok.Any(j => j.JaratSzam == "1"), Is.True);
			Assert.That(budJaratok.Any(j => j.JaratSzam == "2"), Is.True);
		}
	}
}
