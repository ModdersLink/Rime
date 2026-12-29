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
	/// MakoEngineComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMakoEngineComponentData :
		IMEEngineComponentData
	{
		/// <remarks>
		/// SoundRpmGears: 'SoundRpmGear[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISoundRpmGear> SoundRpmGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundRpmGearDownInterpolationTimer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float SoundRpmGearDownInterpolationTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundRpmGearUpInterpolationTimer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float SoundRpmGearUpInterpolationTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
