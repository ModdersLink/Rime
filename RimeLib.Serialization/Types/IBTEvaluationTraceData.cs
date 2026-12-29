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
	/// BTEvaluationTraceData, declared in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBTEvaluationTraceData
	{
		/// <remarks>
		/// Nodes: 'BTNodeEvaluationTraceData[]' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IBTNodeEvaluationTraceData> Nodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'UInt64' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		ulong Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeCount: 'Int32' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		int NodeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
