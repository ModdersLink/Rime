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
	/// WorldAnchorEffectMappingEntry, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IWorldAnchorEffectMappingEntry :
		IDataContainer
	{
		/// <remarks>
		/// AnchorTag: 'UInt64' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ulong AnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effect: 'EffectBlueprint' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IEffectBlueprint? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCount: 'Int32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 3 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		int MaxCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 100.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCullDistanceAsRadius: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool UseCullDistanceAsRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
