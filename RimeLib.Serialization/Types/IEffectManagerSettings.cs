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
	/// EffectManagerSettings, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// Default of SystemSettings.Name: "EffectManager" in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEffectManagerSettings :
		ISystemSettings
	{
		/// <remarks>
		/// MaxNewEffectsPerFrameCount: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 1600 in NFS12, Venice.<br/>
		/// </remarks>
		uint MaxNewEffectsPerFrameCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeToGrowNewEffectsContainer: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 400 in NFS12, Venice.<br/>
		/// </remarks>
		uint SizeToGrowNewEffectsContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectQuality: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 1 in Venice.<br/>
		/// </remarks>
		uint EffectQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
