using UnityEngine;

namespace LSTools
{
	public static class LSParticleExt
	{
		public static void SetStartColor(this ParticleSystem.MainModule main, Color col)
		{
			main.startColor = col;
		}
	}
}
