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
	/// EntityProvider_ShowDebug, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEntityProvider_ShowDebug :
		IEntityProvider
	{
		/// <remarks>
		/// Options: 'DataProviderDebugOptions' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssertCondition: null, Who: null, DebugName: "ProviderDebug", ScreenPosition: { x: 100.0, y: 100.0 }, InstanceIndex: 0, Realm: 2, Log: false } in Beyond, { Who: null, AssertCondition: null, DebugName: "ProviderDebug", ScreenPosition: { X: 100.0, Y: 100.0 }, Realm: 2, InstanceIndex: -1, Log: false } in Glacier, { DebugName: "ProviderDebug", AssertCondition: null, Who: null, ScreenPosition: { x: 100.0, y: 100.0 }, Realm: 2, InstanceIndex: -1, Log: false } in Morrison.<br/>
		/// </remarks>
		IDataProviderDebugOptions Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Param: 'EntityListProvider' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEntityListProvider? Param
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderColor: 'Vec4' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0, w: 0.3 } in Beyond, Morrison, { X: 1.0, Y: 0.0, Z: 0.0, w: 0.3 } in Glacier.<br/>
		/// </remarks>
		IVec4 RenderColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderEntityLocations: 'Boolean' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool RenderEntityLocations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
