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
	/// MatchModifierValueUI, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMatchModifierValueUI :
		IDataContainer
	{
		/// <remarks>
		/// ValueName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string ValueName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreModifier: 'ModifierUIData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlatAmount: 0, AdditiveMultiplier: 0.0 } in Contact.<br/>
		/// </remarks>
		IModifierUIData ScoreModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditsModifier: 'ModifierUIData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlatAmount: 0, AdditiveMultiplier: 0.0 } in Contact.<br/>
		/// </remarks>
		IModifierUIData CreditsModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
