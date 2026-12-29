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
	/// ServerSoldierSettings, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// Default of SystemSettings.Name: "ServerSoldier" in Tunguska.<br/>
	/// </remarks>
	public interface IServerSoldierSettings :
		ISystemSettings
	{
		/// <remarks>
		/// BulletDamageScale: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float BulletDamageScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerHealthScale: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float PlayerHealthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiceAIHeadshotDamageModifier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DiceAIHeadshotDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
