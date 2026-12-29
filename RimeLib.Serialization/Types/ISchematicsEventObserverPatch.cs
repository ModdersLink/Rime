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
	/// SchematicsEventObserverPatch, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ISchematicsEventObserverPatch
	{
		/// <summary>
		/// The type of SchematicsEventObserverPatch.FieldOffset, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// ISchematicsFieldOffset: 'SchematicsFieldOffset' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldOffsetUnion(ushort, ISchematicsFieldOffset);

		/// <remarks>
		/// Function: 'FunctionTypeInfoRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { TypeInfo: null, Asset: null } in Glacier, Morrison.<br/>
		/// </remarks>
		IFunctionTypeInfoRef Function
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePass: 'UpdatePassAsset' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IUpdatePassAsset? UpdatePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'RealmEx' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: -1732356779 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		RealmEx Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldOffset: 'UInt16' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'SchematicsFieldOffset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega, { OffsetOrHash: 65535 } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		FieldOffsetUnion FieldOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecutionDescriptor: 'SchedulableExecutionDescriptorAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISchedulableExecutionDescriptorAsset? ExecutionDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realms: 'RealmEx[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<RealmEx> Realms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
