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
	/// UILevelDamageDescription, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IUILevelDamageDescription :
		IUIItemDescription
	{
		/// <remarks>
		/// Icon: 'SvgImage' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISvgImage? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerDeathTypes: 'PlayerDeathType[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<PlayerDeathType> PlayerDeathTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelDamageSid: 'LocalizedStringId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? LevelDamageSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
