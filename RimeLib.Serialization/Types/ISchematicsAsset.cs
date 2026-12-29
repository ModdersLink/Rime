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
	/// SchematicsAsset, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ISchematicsAsset :
		ISchematicsBaseAsset
	{
		/// <summary>
		/// The type of SchematicsAsset.TweakerFunction, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFunctionTypeInfoRef: 'FunctionTypeInfoRef' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// TypeRef: 'TypeRef' from Incom, Walrus.<br/>
		/// </remarks>
		public union TweakerFunctionUnion(IFunctionTypeInfoRef, TypeRef);

		/// <summary>
		/// The type of SchematicsAsset.ConstructorFunction, which differs between games.
		/// </summary>
		/// <remarks>
		/// TypeRef: 'TypeRef' from Incom, Walrus.<br/>
		/// IFunctionTypeInfoRef: 'FunctionTypeInfoRef' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union ConstructorFunctionUnion(TypeRef, IFunctionTypeInfoRef);

		/// <summary>
		/// The type of SchematicsAsset.DestructorFunction, which differs between games.
		/// </summary>
		/// <remarks>
		/// TypeRef: 'TypeRef' from Incom, Walrus.<br/>
		/// IFunctionTypeInfoRef: 'FunctionTypeInfoRef' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union DestructorFunctionUnion(TypeRef, IFunctionTypeInfoRef);

		/// <remarks>
		/// TweakerFunction: 'FunctionTypeInfoRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'TypeRef' in Incom, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Kingston, PVZGW3, { TypeInfo: null, Asset: null } in Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		TweakerFunctionUnion TweakerFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstFields: 'ConstField[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IConstField> ConstFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoCreatedFields: 'AutoCreatedField[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IAutoCreatedField> AutoCreatedFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceType: 'TypeRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		TypeRef InstanceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventObservers: 'EventObserverEntry[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IEventObserverEntry> EventObservers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoCreatedDispatchers: 'AutoCreatedDispatcher[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IAutoCreatedDispatcher> AutoCreatedDispatchers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicationDatas: 'SchematicsReplicationData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ISchematicsReplicationData?> ReplicationDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndexedFunctions: 'FunctionTypeInfoRef[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IFunctionTypeInfoRef> IndexedFunctions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchData: 'SchematicsPatchData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ISchematicsPatchData? PatchData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'SchematicsTypeData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISchematicsTypeData? Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtractedGraphs: 'ExtractedGraph[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IExtractedGraph> ExtractedGraphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf53281ee: 'FunctionTypeInfoRef[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IFunctionTypeInfoRef> _field_0xf53281ee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa37dd25a: 'FunctionTypeInfoRef[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IFunctionTypeInfoRef> _field_0xa37dd25a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualFunctions: 'FunctionTypeInfoRef[]' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IFunctionTypeInfoRef> VirtualFunctions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstructorFunction: 'TypeRef' in Incom, Walrus, 'FunctionTypeInfoRef' in PVZGW3, Roboto.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, none in PVZGW3, Roboto.<br/>
		/// Default: { Asset: null, TypeInfo: null } in PVZGW3, { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ConstructorFunctionUnion ConstructorFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructorFunction: 'TypeRef' in Incom, Walrus, 'FunctionTypeInfoRef' in PVZGW3, Roboto.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, none in PVZGW3, Roboto.<br/>
		/// Default: { Asset: null, TypeInfo: null } in PVZGW3, { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		DestructorFunctionUnion DestructorFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Observers: 'EventObserverEntry[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IEventObserverEntry> Observers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSubscribers: 'EventSubscriberEntry[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// </remarks>
		IList<IEventSubscriberEntry> EventSubscribers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
