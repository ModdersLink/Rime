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
	/// CharacterBehaviorChoice, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface ICharacterBehaviorChoice
	{
		/// <remarks>
		/// ChoiceID: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint ChoiceID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChoiceName: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference ChoiceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BTEvalFunc' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBTEvalFunc? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
