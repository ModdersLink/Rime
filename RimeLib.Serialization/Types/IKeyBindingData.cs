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
	/// KeyBindingData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IKeyBindingData :
		IIOptionData
	{
		/// <summary>
		/// The type of KeyBindingData.AvailabilityExpression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceExpressionGraphBase?: 'DiceExpressionGraphBase' from Glacier.<br/>
		/// IDiceExpression?: 'DiceExpression' from Kingston.<br/>
		/// </remarks>
		public union AvailabilityExpressionUnion(IDiceExpressionGraphBase?, IDiceExpression?);

		/// <remarks>
		/// AvailabilityExpression: 'DiceExpressionGraphBase' in Glacier, 'DiceExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		AvailabilityExpressionUnion AvailabilityExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionMapId: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string ActionMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Device: 'KeyBindingsDataDevice' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		KeyBindingsDataDevice Device
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptIdentifier: 'InputConceptIdentifier' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1384368388 in Glacier, Kingston.<br/>
		/// </remarks>
		InputConceptIdentifier ConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
