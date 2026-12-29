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
	/// BlackboardVariableBindingData, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBlackboardVariableBindingData
	{
		/// <remarks>
		/// VariableTypeInfo: 'TypeInfoRef' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC25, FC26, Madden25, Madden26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		ITypeInfoRef VariableTypeInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardInstanceGuid: 'Guid' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		Guid BlackboardInstanceGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableType: 'BlackboardVariableType' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardVariableType VariableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableIndex: 'UInt32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint VariableIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableNameHash: 'UInt32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint VariableNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardIndex: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint BlackboardIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blackboardIndex: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint blackboardIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
