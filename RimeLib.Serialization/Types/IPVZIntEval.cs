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
	/// PVZIntEval, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZIntEval :
		IPVZBTreeBoolProvider
	{
		/// <summary>
		/// The type of PVZIntEval.Value, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from PVZGW2.<br/>
		/// IInstanceDataInt: 'InstanceDataInt' from PVZGW3.<br/>
		/// </remarks>
		public union ValueUnion(int, IInstanceDataInt);

		/// <remarks>
		/// Condition: 'IntegerProvider' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IIntegerProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompareType: 'CompareType' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		CompareType CompareType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in PVZGW2, 'InstanceDataInt' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: 0 in PVZGW2, { DefaultValue: 0, Override: -1 } in PVZGW3.<br/>
		/// </remarks>
		ValueUnion Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
