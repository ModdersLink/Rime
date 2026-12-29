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
	/// FlairSlot, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IFlairSlot :
		IBaseConfig
	{
		/// <remarks>
		/// FlairBlueprintBundleReference: 'BlueprintBundleReference' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Parents: null, Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Incom.<br/>
		/// </remarks>
		IBlueprintBundleReference FlairBlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlairSlotId: 'FlairSlotType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		FlairSlotType FlairSlotId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
