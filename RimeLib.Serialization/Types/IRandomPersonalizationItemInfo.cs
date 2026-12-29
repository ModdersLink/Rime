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
	/// RandomPersonalizationItemInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IRandomPersonalizationItemInfo
	{
		/// <remarks>
		/// DisplayData: 'RandomPersonalizationItemDisplayData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Icon: null, DescriptionStringId: 0, NameStringId: 0 } in Morrison.<br/>
		/// </remarks>
		IRandomPersonalizationItemDisplayData DisplayData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuidId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid GuidId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
