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
	/// StatQueryInfo, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IStatQueryInfo
	{
		/// <remarks>
		/// StatEvent: 'StatEvent' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 213 in PVZGW2.<br/>
		/// </remarks>
		StatEvent StatEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamX: 'StatsCategoryBaseData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IStatsCategoryBaseData? ParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamY: 'StatsCategoryBaseData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IStatsCategoryBaseData? ParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriteriaType: 'CriteriaType' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 7 in PVZGW2.<br/>
		/// </remarks>
		CriteriaType CriteriaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatString: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string StatString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEventData: 'StatEventData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatEventData? StatEventData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'CriteriaTypeData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ICriteriaTypeData? Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
