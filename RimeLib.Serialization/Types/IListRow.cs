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
	/// ListRow, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IListRow :
		IDataContainer
	{
		/// <summary>
		/// The type of ListRow.RowTemplate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from PVZGW2.<br/>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from PVZGW3.<br/>
		/// </remarks>
		public union RowTemplateUnion(IUIWidgetBlueprint?, IRimeWidgetBlueprint?);

		/// <remarks>
		/// RowTemplate: 'UIWidgetBlueprint' in PVZGW2, 'RimeWidgetBlueprint' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		RowTemplateUnion RowTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'GamePlatform[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<GamePlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideInRetail: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool HideInRetail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
