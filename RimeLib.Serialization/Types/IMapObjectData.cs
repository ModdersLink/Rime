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
	/// MapObjectData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IMapObjectData
	{
		/// <remarks>
		/// WorldTransform: 'LinearTransform' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7499c904: 'DingoInteractHandler' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Interactable: { _field_0x69213344: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, _field_0x07bda7c5: null, _field_0xf110e0d7: "", Name: { StringId: "" }, PlayerInputAction: null, Action: null, _field_0x029ff53d: "", Mode: 0 }, _field_0xe7443c44: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, _field_0x07bda7c5: null, _field_0xf110e0d7: "", Name: { StringId: "" }, PlayerInputAction: null, Action: null, _field_0x029ff53d: "", Mode: 0 }, IsFocused: false, _field_0x4b8aaa8c: true, _field_0x06634327: false }, Focusable: { Focusable: { Dependencies: null, Predicate: null, _field_0xb5c2f9ee: null, Inverse: false }, AudioStyle: { DefaultValue: null, ValueContext: 0 }, ElementId: "", _field_0x25a146fb: null, _field_0x31921d51: null, _field_0xaee61fec: null }, Metadata: { DefaultValue: null, ValueContext: 0 }, State: { _field_0xdf83a662: { _field_0xfca7cd25: 0.0, _field_0x071ce614: false, _field_0x2a9df321: false, _field_0x75a41217: false }, _field_0xc56bd259: { _field_0xfca7cd25: 0.0, _field_0x071ce614: false, _field_0x2a9df321: false, _field_0x75a41217: false } }, FocusOnHover: true } in Dingo.<br/>
		/// </remarks>
		IDingoInteractHandler _field_0x7499c904
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdefca938: 'DataModelReference' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { DefaultValue: null, ValueContext: 0 } in Dingo.<br/>
		/// </remarks>
		IDataModelReference _field_0xdefca938
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoiTypeData: 'UInt64' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ulong PoiTypeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'TextureBaseAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ITextureBaseAsset? Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEcsEntityHandle Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemSize: 'Vec2' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 ItemSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldOrientation: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float WorldOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoiType: 'DingoMapPOIType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DingoMapPOIType PoiType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ElementKey: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint ElementKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicLocation: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DynamicLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x86d3b99c: 'DingoInteractHandler' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { Interactable: { PrimaryAction: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, Name: { StringId: "" }, _field_0xb1e14cd6: "", _field_0x0169c2db: null, Action: null, ActionId: "", PlayerInputAction: null, Mode: 0 }, SecondaryAction: { AudioStyle: { DefaultValue: null, ValueContext: 0 }, Name: { StringId: "" }, _field_0xb1e14cd6: "", _field_0x0169c2db: null, Action: null, ActionId: "", PlayerInputAction: null, Mode: 0 }, _field_0x4b3146e9: true, IsFocused: false, _field_0x38f7355f: false }, Focusable: { Focusable: { Dependencies: null, Predicate: null, _field_0x0cf7505b: null, Inverse: false }, AudioStyle: { DefaultValue: null, ValueContext: 0 }, OnUnfocus: null, OnFocus: null, ElementId: "", _field_0xcdb13774: null }, Metadata: { DefaultValue: null, ValueContext: 0 }, State: { PrimaryActionState: { _field_0x0a60a3c5: 0.0, _field_0xb928f98c: false, _field_0xd028c8d3: false, _field_0x0375a40e: false }, SecondaryActionState: { _field_0x0a60a3c5: 0.0, _field_0xb928f98c: false, _field_0xd028c8d3: false, _field_0x0375a40e: false } }, FocusOnHover: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoInteractHandler _field_0x86d3b99c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5e7ee0fd: 'DataModelReference' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { DefaultValue: null, ValueContext: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDataModelReference _field_0x5e7ee0fd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
