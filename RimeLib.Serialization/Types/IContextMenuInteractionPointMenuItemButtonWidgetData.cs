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
	/// ContextMenuInteractionPointMenuItemButtonWidgetData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IContextMenuInteractionPointMenuItemButtonWidgetData :
		IInteractionPointMenuItemButtonWidgetData
	{
		/// <summary>
		/// The type of ContextMenuInteractionPointMenuItemButtonWidgetData.ItemDataType, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITypeInfoRef: 'TypeInfoRef' from Excalibur, Roboto.<br/>
		/// uint: 'UInt32' from Genesis.<br/>
		/// </remarks>
		public union ItemDataTypeUnion(ITypeInfoRef, uint);

		/// <remarks>
		/// ItemDataType: 'TypeInfoRef' in Excalibur, Roboto, 'UInt32' in Genesis.<br/>
		/// Flags: none in Excalibur, Roboto, Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Excalibur, 0 in Genesis, { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ItemDataTypeUnion ItemDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ButtonPressedAction: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint ButtonPressedAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Locked: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool Locked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
