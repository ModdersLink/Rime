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
	/// DingoInputAction, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoInputAction
	{
		/// <summary>
		/// The type of DingoInputAction.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x13664d1c: '_type_0x13664d1c' from Dingo.<br/>
		/// _type_0x351eaba8: '_type_0x351eaba8' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ActionUnion(_type_0x13664d1c, _type_0x351eaba8);

		/// <remarks>
		/// AudioStyle: 'DataModelReference' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { DefaultValue: null, ValueContext: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDataModelReference AudioStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x07bda7c5: 'PlayerInputAction' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IPlayerInputAction? _field_0x07bda7c5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf110e0d7: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xf110e0d7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'LocalizedStringValue' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { StringId: "" } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILocalizedStringValue Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerInputAction: 'PlayerInputAction' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlayerInputAction? PlayerInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: '_type_0x13664d1c' in Dingo, '_type_0x351eaba8' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x029ff53d: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x029ff53d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'DingoInputMode' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DingoInputMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb1e14cd6: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string _field_0xb1e14cd6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0169c2db: 'PlayerInputAction' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlayerInputAction? _field_0x0169c2db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionId: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string ActionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
