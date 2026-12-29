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
	/// PersistentValueEntityData, declared in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IPersistentValueEntityData :
		IEntityData
	{
		/// <remarks>
		/// DefaultValue: 'Int32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		int DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalSharedID: 'PersistentValueAsset' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IPersistentValueAsset? OptionalSharedID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadValueOnCreate: 'Boolean' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool LoadValueOnCreate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveValueOnShutdown: 'Boolean' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool SaveValueOnShutdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
