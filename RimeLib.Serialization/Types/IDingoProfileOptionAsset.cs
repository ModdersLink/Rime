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
	/// DingoProfileOptionAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoProfileOptionAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DingoProfileOptionAsset.Constraint, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x05be458f?: '_type_0x05be458f' from Dingo.<br/>
		/// I_type_0xa4b17e39?: '_type_0xa4b17e39' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ConstraintUnion(I_type_0x05be458f?, I_type_0xa4b17e39?);

		/// <remarks>
		/// DefaultValue: 'BoxedValueRef' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		BoxedValueRef DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingKey: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string SettingKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Constraint: '_type_0x05be458f' in Dingo, '_type_0xa4b17e39' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ConstraintUnion Constraint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f5b4de2: 'DingoProfileLocation' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		DingoProfileLocation _field_0x3f5b4de2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2f3f7294: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x2f3f7294
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2ff3c77d: 'DingoProfileLocation' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		DingoProfileLocation _field_0x2ff3c77d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
