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
	/// DingoInteractHandler, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoInteractHandler
	{
		/// <summary>
		/// The type of DingoInteractHandler.Focusable, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x38889768: '_type_0x38889768' from Dingo.<br/>
		/// I_type_0x344c198a: '_type_0x344c198a' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union FocusableUnion(I_type_0x38889768, I_type_0x344c198a);

		/// <remarks>
		/// Interactable: 'DingoInteractable' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x69213344: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, _field_0x07bda7c5: null, _field_0xf110e0d7: "", Name: { StringId: "" }, PlayerInputAction: null, Action: null, _field_0x029ff53d: "", Mode: 0 }, _field_0xe7443c44: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, _field_0x07bda7c5: null, _field_0xf110e0d7: "", Name: { StringId: "" }, PlayerInputAction: null, Action: null, _field_0x029ff53d: "", Mode: 0 }, IsFocused: false, _field_0x4b8aaa8c: true, _field_0x06634327: false } in Dingo, { PrimaryAction: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, Name: { StringId: "" }, _field_0xb1e14cd6: "", _field_0x0169c2db: null, Action: null, ActionId: "", PlayerInputAction: null, Mode: 0 }, SecondaryAction: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, Name: { StringId: "" }, _field_0xb1e14cd6: "", _field_0x0169c2db: null, Action: null, ActionId: "", PlayerInputAction: null, Mode: 0 }, _field_0x4b3146e9: true, IsFocused: false, _field_0x38f7355f: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoInteractable Interactable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Focusable: '_type_0x38889768' in Dingo, '_type_0x344c198a' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Focusable: { Dependencies: null, Predicate: null, _field_0xb5c2f9ee: null, Inverse: false }, AudioStyle: { DefaultValue: null, ValueContext: 0 }, ElementId: "", _field_0x25a146fb: null, _field_0x31921d51: null, _field_0xaee61fec: null } in Dingo, { Focusable: { Dependencies: null, Predicate: null, _field_0x0cf7505b: null, Inverse: false }, AudioStyle: { DefaultValue: null, ValueContext: 0 }, OnUnfocus: null, OnFocus: null, ElementId: "", _field_0xcdb13774: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		FocusableUnion Focusable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Metadata: 'DataModelReference' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { DefaultValue: null, ValueContext: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDataModelReference Metadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'DingoInteractState' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xdf83a662: { _field_0xfca7cd25: 0.0, _field_0x071ce614: false, _field_0x2a9df321: false, _field_0x75a41217: false }, _field_0xc56bd259: { _field_0xfca7cd25: 0.0, _field_0x071ce614: false, _field_0x2a9df321: false, _field_0x75a41217: false } } in Dingo, { PrimaryActionState: { _field_0x0a60a3c5: 0.0, _field_0xb928f98c: false, _field_0xd028c8d3: false, _field_0x0375a40e: false }, SecondaryActionState: { _field_0x0a60a3c5: 0.0, _field_0xb928f98c: false, _field_0xd028c8d3: false, _field_0x0375a40e: false } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoInteractState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusOnHover: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool FocusOnHover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
