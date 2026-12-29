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
	/// DiceUIExpressionEntityBaseData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIExpressionEntityBaseData :
		IDiceExpressionWrapperEntityBaseData
	{
		/// <summary>
		/// The type of DiceUIExpressionEntityBaseData.ExecutionIntervalUnit, which differs between games.
		/// </summary>
		/// <remarks>
		/// DiceUIExpressionEntityExecutionIntervalUnit: 'DiceUIExpressionEntityExecutionIntervalUnit' from Glacier.<br/>
		/// DiceExpressionWrapperExecutionIntervalUnit: 'DiceExpressionWrapperExecutionIntervalUnit' from Kingston.<br/>
		/// </remarks>
		public union ExecutionIntervalUnitUnion(DiceUIExpressionEntityExecutionIntervalUnit, DiceExpressionWrapperExecutionIntervalUnit);

		/// <remarks>
		/// ExecutionIntervalUnit: 'DiceUIExpressionEntityExecutionIntervalUnit' in Glacier, 'DiceExpressionWrapperExecutionIntervalUnit' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		ExecutionIntervalUnitUnion ExecutionIntervalUnit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecutionInterval: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		float ExecutionInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecutionMode: 'DiceUIExpressionExecutionMode' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		DiceUIExpressionExecutionMode ExecutionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CacheContext: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool CacheContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x98f78a7b: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool _field_0x98f78a7b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerExecutionOnObservablePropertyChanges: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool TriggerExecutionOnObservablePropertyChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf84f420d: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool _field_0xf84f420d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
