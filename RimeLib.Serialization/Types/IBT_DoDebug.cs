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
	/// BT_DoDebug, declared in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_DoDebug :
		IBTTaskFunc
	{
		/// <remarks>
		/// DebugString: 'CString' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string DebugString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugOutputType: 'EBTDebug_Type' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison, PVZGW2, PVZGW3, none in NFS12.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		EBTDebug_Type DebugOutputType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddAsDeltaBookmark: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AddAsDeltaBookmark
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugReturnTrue: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: true in PVZGW2.<br/>
		/// </remarks>
		bool DebugReturnTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
