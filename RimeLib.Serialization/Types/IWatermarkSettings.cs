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
	/// WatermarkSettings, declared in Incom, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, ValueType in Morrison.<br/>
	/// </remarks>
	public interface IWatermarkSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// UpdateOrder: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1000 in Incom.<br/>
		/// </remarks>
		int UpdateOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkScreenBlueprint: 'UIWidgetBlueprint' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IUIWidgetBlueprint? WatermarkScreenBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkScreenData: 'WSUICppScreenData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IWSUICppScreenData? WatermarkScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkFallbackNameString: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "DevOnly" in Morrison.<br/>
		/// </remarks>
		string WatermarkFallbackNameString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkBuildIdentifier: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string WatermarkBuildIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkMovementInterval: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.0 in Morrison.<br/>
		/// </remarks>
		float WatermarkMovementInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool WatermarkEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
