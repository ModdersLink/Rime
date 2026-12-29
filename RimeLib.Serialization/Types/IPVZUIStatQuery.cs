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
	/// PVZUIStatQuery, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZUIStatQuery
	{
		/// <remarks>
		/// StatName: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string StatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatNameSid: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string StatNameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatFormat: 'UIStatFormatType' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		UIStatFormatType StatFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatReference: 'CriteriaData' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		ICriteriaData? StatReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatGenerated: 'CriteriaData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ICriteriaData? StatGenerated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideParamX: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool OverrideParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideParamY: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool OverrideParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
