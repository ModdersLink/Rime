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
	/// PA2AttitudeAsset, declared in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IPA2AttitudeAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ActiveGameState: 'AntRef' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Incom, Talladega, Walrus, none in FC25, FC26, Glacier, Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, Incom, Walrus, { AssetRef: null } in FC25, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		IAntRef ActiveGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTargetMinDuration: 'Float32' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: 45.0 in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float PrimaryTargetMinDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTargetTimeoutMin: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: -1.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PrimaryTargetTimeoutMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTargetTimeoutMax: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: -1.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PrimaryTargetTimeoutMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTargetIgnoreMin: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 3.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PrimaryTargetIgnoreMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTargetIgnoreMax: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 5.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PrimaryTargetIgnoreMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
