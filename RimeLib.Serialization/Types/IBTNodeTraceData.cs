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
	/// BTNodeTraceData, declared in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBTNodeTraceData
	{
		/// <remarks>
		/// NodeText: 'CString' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, PVZGW3, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		string NodeText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartitionGuid: 'Guid' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		Guid PartitionGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TreeDepth: 'Int32' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int TreeDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeType: 'ENodeType' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		ENodeType NodeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstChildIndex: 'Int32' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: -1 in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		int FirstChildIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstSiblingIndex: 'Int32' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: -1 in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		int FirstSiblingIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnValue: 'ENodeState' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		ENodeState ReturnValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DidEvaluate: 'Boolean' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool DidEvaluate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TreeHeight: 'Int32' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		int TreeHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentIndex: 'Int32' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		int ParentIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
