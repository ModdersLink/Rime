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
	/// UIHeroDefeatedEvent, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IUIHeroDefeatedEvent :
		IUIGameEvent
	{
		/// <remarks>
		/// KillerTeamId: 'TeamId' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		TeamId KillerTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroName: 'LocalizedStringId' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedStringId? HeroName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillerName: 'LocalizedString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedString? KillerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VictimName: 'LocalizedString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedString? VictimName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VictimTeamId: 'TeamId' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		TeamId VictimTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
