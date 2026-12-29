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
	/// HostedModeBackendInfo, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IHostedModeBackendInfo
	{
		/// <summary>
		/// The type of HostedModeBackendInfo.BackendType, which differs between games.
		/// </summary>
		/// <remarks>
		/// BackendType: 'BackendType' from PVZGW2.<br/>
		/// OnlineBackend: 'OnlineBackend' from PVZGW3.<br/>
		/// </remarks>
		public union BackendTypeUnion(BackendType, OnlineBackend);

		/// <remarks>
		/// HostedMode: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string HostedMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackendType: 'BackendType' in PVZGW2, 'OnlineBackend' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BackendTypeUnion BackendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
