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
	/// PayloadDeterminismInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPayloadDeterminismInfo
	{
		/// <remarks>
		/// Parameters: 'PayloadParameters' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ExcludedTags: null, AllowedTags: null, MandatoryTags: null, CreatureScoreRange: { Max: -1.0, Min: -1.0 } } in Morrison.<br/>
		/// </remarks>
		IPayloadParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureName: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int CreatureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
