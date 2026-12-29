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
	/// EcsReferenceDataContextComponent, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IEcsReferenceDataContextComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of EcsReferenceDataContextComponent.ComponentType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IClassInfoAsset?: 'ClassInfoAsset' from FC25.<br/>
		/// IClassInfoRef: 'ClassInfoRef' from FC26, Glacier.<br/>
		/// </remarks>
		public union ComponentTypeUnion(IClassInfoAsset?, IClassInfoRef);

		/// <remarks>
		/// ContextName: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string ContextName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideContextName: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string OverrideContextName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EcsEntityHandle' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { State: 0 } in FC25.<br/>
		/// </remarks>
		IEcsEntityHandle Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentType: 'ClassInfoAsset' in FC25, 'ClassInfoRef' in FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		ComponentTypeUnion ComponentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentTypeGuid: 'Guid' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25.<br/>
		/// </remarks>
		Guid ComponentTypeGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceEntity: 'EcsEntityHandle' in FC26, Glacier.<br/>
		/// Flags: Blittable in FC26, Glacier.<br/>
		/// Default: { State: 0 } in FC26, Glacier.<br/>
		/// </remarks>
		IEcsEntityHandle ReferenceEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
