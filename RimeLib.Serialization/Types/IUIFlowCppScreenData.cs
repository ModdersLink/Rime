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
	/// UIFlowCppScreenData, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
	/// </remarks>
	public interface IUIFlowCppScreenData :
		IUIViewAsset
	{
		/// <remarks>
		/// RenderPass: 'UIScreenRenderingPass' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, PVZGW1, Warsaw, 3 in PVZGW2.<br/>
		/// </remarks>
		UIScreenRenderingPass RenderPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenData: 'UICppScreenData' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IUICppScreenData? ScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootWidget: 'UIWidgetBlueprint' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IUIWidgetBlueprint? RootWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTarget: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool RenderTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
