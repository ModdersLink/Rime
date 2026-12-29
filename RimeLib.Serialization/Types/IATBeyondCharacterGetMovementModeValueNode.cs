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
	/// ATBeyondCharacterGetMovementModeValueNode, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IATBeyondCharacterGetMovementModeValueNode :
		IATValueNode
	{
		/// <remarks>
		/// MovementMode: 'ATIntegerOutput' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IATIntegerOutput? MovementMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modes: 'MovementModeCondition[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IMovementModeCondition> Modes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMovementMode: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int DefaultMovementMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
