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
	/// SchedulableJsonAsset, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableJsonAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultJson: 'CString' in Incom, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: "" in Incom, PVZGW3.<br/>
		/// </remarks>
		string DefaultJson
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Schema: 'SchedulableHeader' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		ISchedulableHeader? Schema
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchedulableId: 'CString' in Incom, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: "" in Incom, PVZGW3.<br/>
		/// </remarks>
		string SchedulableId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
