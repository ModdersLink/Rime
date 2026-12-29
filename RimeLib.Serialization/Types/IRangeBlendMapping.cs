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
	/// RangeBlendMapping, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden26.<br/>
	/// </remarks>
	public interface IRangeBlendMapping
	{
		/// <remarks>
		/// BaseMappingData: 'BlendMappingData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { NodeName: "", LoadoutSlot: 0 } in Madden26.<br/>
		/// </remarks>
		IBlendMappingData BaseMappingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ranges: 'RangeToBlendNodeMap[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IRangeToBlendNodeMap> Ranges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledValue: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float DisabledValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
