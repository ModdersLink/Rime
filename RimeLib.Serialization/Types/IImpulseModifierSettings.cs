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
	/// ImpulseModifierSettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IImpulseModifierSettings :
		IDataContainer
	{
		/// <remarks>
		/// ImpulseModifiers: 'ImpulseModifiers[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IImpulseModifiers> ImpulseModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseModifiersOccupied: 'ImpulseModifiers' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { ImpulseDirectionAddition: { X: 0.0, Y: 0.0, Z: 0.0 }, ImpulseMagnitudeModifier: 1.0 } in Kingston.<br/>
		/// </remarks>
		IImpulseModifiers ImpulseModifiersOccupied
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseModifiersUnoccupied: 'ImpulseModifiers' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { ImpulseDirectionAddition: { X: 0.0, Y: 0.0, Z: 0.0 }, ImpulseMagnitudeModifier: 1.0 } in Kingston.<br/>
		/// </remarks>
		IImpulseModifiers ImpulseModifiersUnoccupied
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
