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
	/// TeamCompositionErrorMessage, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ITeamCompositionErrorMessage :
		IDataContainer
	{
		/// <remarks>
		/// Classes: 'StarshipClass[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<StarshipClass> Classes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageStringId: 'LocalizedStringId' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedStringId? MessageStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumRequired: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int NumRequired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumInTeam: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int NumInTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
