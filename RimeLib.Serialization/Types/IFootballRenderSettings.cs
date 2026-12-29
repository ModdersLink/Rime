///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// FootballRenderSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballRenderSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of FootballRenderSettings.Quality, which differs between games.
		/// </summary>
		/// <remarks>
		/// QualityLevel: 'QualityLevel' from Madden25.<br/>
		/// ExtendedQualityLevel: 'ExtendedQualityLevel' from Madden26.<br/>
		/// </remarks>
		public union QualityUnion(QualityLevel, ExtendedQualityLevel);

		/// <remarks>
		/// Quality: 'QualityLevel' in Madden25, 'ExtendedQualityLevel' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in Madden25, 3 in Madden26.<br/>
		/// </remarks>
		QualityUnion Quality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FogQuality: 'QualityLevel' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		QualityLevel FogQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackBufferResolution: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2160 in Madden26.<br/>
		/// </remarks>
		int BackBufferResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreloadLiteForceSuperSimMode: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool PreloadLiteForceSuperSimMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
