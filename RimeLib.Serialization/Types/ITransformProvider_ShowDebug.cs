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
	/// TransformProvider_ShowDebug, declared in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITransformProvider_ShowDebug :
		ITransformProvider
	{
		/// <remarks>
		/// Options: 'DataProviderDebugOptions' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Default: { AssertCondition: null, Who: null, DebugName: "ProviderDebug", ScreenPosition: { x: 100.0, y: 100.0 }, InstanceIndex: 0, Realm: 2, Log: false } in Beyond, { Who: null, InstanceIndex: 0, Realm: 2, DebugName: "ProviderDebug", ScreenPosition: { x: 100.0, y: 100.0 }, AssertCondition: null, Log: false } in Contact, { Who: null, AssertCondition: null, DebugName: "ProviderDebug", ScreenPosition: { X: 100.0, Y: 100.0 }, Realm: 2, InstanceIndex: -1, Log: false } in Glacier, { DebugName: "ProviderDebug", AssertCondition: null, Who: null, ScreenPosition: { x: 100.0, y: 100.0 }, Realm: 2, InstanceIndex: -1, Log: false } in Morrison, { Who: null, ContextIndex: 0, Realm: 2, DebugName: "ProviderDebug", ScreenPosition: { x: 100.0, y: 100.0 }, Log: false } in PVZGW2, { Who: null, AssertCondition: null, ScreenPosition: { x: 100.0, y: 100.0 }, InstanceIndex: 0, Realm: 2, DebugName: "ProviderDebug", Log: false } in PVZGW3.<br/>
		/// </remarks>
		IDataProviderDebugOptions Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Param: 'TransformProvider' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ITransformProvider? Param
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTransform: 'Boolean' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Glacier, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool RenderTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
