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
	/// ComponentFieldInfo, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IComponentFieldInfo
	{
		/// <summary>
		/// The type of ComponentFieldInfo.ChildPath, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEcsEntityPath: 'EcsEntityPath' from Beyond, Excalibur, Kingston, Madden25, Morrison.<br/>
		/// IEcsEntityRef: 'EcsEntityRef' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union ChildPathUnion(IEcsEntityPath, IEcsEntityRef);

		/// <remarks>
		/// ChildPath: 'EcsEntityPath' in Beyond, Excalibur, Kingston, Madden25, Morrison, 'EcsEntityRef' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { PathToPrefab: null, EntityId: "00000000-0000-0000-0000-000000000000", RootPrefab: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Madden25, Morrison, { Path: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ChildPathUnion ChildPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentType: 'EcsComponentType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { TypeRef: { Asset: null, TypeInfo: null }, Asset: null } in Beyond, Excalibur, Kingston, { TypeRef: { Asset: null, TypeInfo: null } } in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, { TypeRef: { TypeInfo: null, Asset: null } } in Glacier, { TypeRef: { TypeInfo: null, Asset: null }, Asset: null } in Morrison.<br/>
		/// </remarks>
		IEcsComponentType ComponentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldName: 'CString' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: "" in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		string FieldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldHash: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint FieldHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
