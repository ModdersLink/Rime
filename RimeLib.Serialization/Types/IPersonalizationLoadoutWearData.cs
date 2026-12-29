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
	/// PersonalizationLoadoutWearData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationLoadoutWearData
	{
		/// <remarks>
		/// Wear: 'PersonalizationWearData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersonalizationWearData? Wear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WearId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid WearId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
