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
	/// UIObjectTagTypeInfo, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IUIObjectTagTypeInfo
	{
		/// <summary>
		/// The type of UIObjectTagTypeInfo.ScreenEntityBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIScreenRenderEntityData?: 'UIScreenRenderEntityData' from PVZGW2.<br/>
		/// IRimeScreenRenderEntityData?: 'RimeScreenRenderEntityData' from PVZGW3.<br/>
		/// </remarks>
		public union ScreenEntityBlueprintUnion(IUIScreenRenderEntityData?, IRimeScreenRenderEntityData?);

		/// <remarks>
		/// TagType: 'UIObjectTagType' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 1 in PVZGW2.<br/>
		/// </remarks>
		UIObjectTagType TagType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenEntityBlueprint: 'UIScreenRenderEntityData' in PVZGW2, 'RimeScreenRenderEntityData' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ScreenEntityBlueprintUnion ScreenEntityBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectTagType: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int ObjectTagType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
