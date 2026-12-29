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
	/// MatchControlData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMatchControlData :
		IEntityData
	{
		/// <remarks>
		/// LevelToLoad: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string LevelToLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchSettings: 'MatchSettings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMatchSettings? MatchSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedPlayerUIData: 'MPSquadmateUIData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMPSquadmateUIData? SelectedPlayerUIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPrivate: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsPrivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
