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
	/// TestCaseDataAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ITestCaseDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TestCaseData: 'TestCaseData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { TestGroup: "", EnabledPlatforms: null, TestAuthorName: "", FailureMessage: "", TestCaseName: "", Description: "", TimeOut: 20.0, CleanupTimeout: 0.0, Stable: true, Enabled: true } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, { _field_0x025771c3: "", _field_0x91d79bdd: null, _field_0x18bd05b7: "", Description: "", _field_0xb117567e: "", _field_0xc87f3ed4: null, FailureMessage: "", Timeout: 20.0, CleanupTimeout: 0.0, Stable: true, Enabled: true } in Dingo, { TestGroup: "", Description: "", EnabledPlatforms: null, TestCaseName: "", FailureMessage: "", TestAuthorName: "", DisabledPlatforms: null, CleanupTimeout: 0.0, Timeout: 20.0, Stable: true, Enabled: true } in Dingo_1.0.32.5, { EnabledPlatforms: null, Description: "", FailureMessage: "", TestCaseName: "", TestAuthorName: "", TestGroup: "", CleanupTimeout: 0.0, Timeout: 20.0, Enabled: true, Stable: true } in Glacier, { TestGroup: "", EnabledPlatforms: null, TestAuthorName: "", FailureMessage: "", TestCaseName: "", Description: "", Timeout: 20.0, CleanupTimeout: 0.0, Stable: true, Enabled: true } in Kingston, { TestCaseName: "", Description: "", EnabledPlatforms: null, FailureMessage: "", TestGroup: "", TestAuthorName: "", TimeOut: 20.0, CleanupTimeout: 0.0, Stable: true, Enabled: true } in Morrison.<br/>
		/// </remarks>
		ITestCaseData TestCaseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerEventOnlyOnEcsEntity: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool TriggerEventOnlyOnEcsEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RealmType: 'Realm' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		Realm RealmType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'RealmEx' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1089497207 in Madden25.<br/>
		/// </remarks>
		RealmEx Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
