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
	/// MaterialItemProviderEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMaterialItemProviderEntityData :
		IMenuPanelItemProviderEntityData
	{
		/// <summary>
		/// The type of MaterialItemProviderEntityData.InitialBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from Excalibur, Roboto.<br/>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from Genesis.<br/>
		/// </remarks>
		public union InitialBlueprintUnion(IRimeWidgetBlueprint?, IUIWidgetBlueprint?);

		/// <summary>
		/// The type of MaterialItemProviderEntityData.RecentBluerpint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from Excalibur, Roboto.<br/>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from Genesis.<br/>
		/// </remarks>
		public union RecentBluerpintUnion(IRimeWidgetBlueprint?, IUIWidgetBlueprint?);

		/// <remarks>
		/// BaseColor: 'Vec3' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IVec3 BaseColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialBlueprint: 'RimeWidgetBlueprint' in Excalibur, Roboto, 'UIWidgetBlueprint' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		InitialBlueprintUnion InitialBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecentBluerpint: 'RimeWidgetBlueprint' in Excalibur, Roboto, 'UIWidgetBlueprint' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		RecentBluerpintUnion RecentBluerpint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayPresetsOnly: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool DisplayPresetsOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
