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
	/// ScoreManagerEntityData, declared in Contact, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Jupiter.<br/>
	/// </remarks>
	public interface IScoreManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ScoreActivity: 'ActivityDefinition' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IActivityDefinition? ScoreActivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTypesOrbitNames: 'EnemyTypeOrbitName[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IEnemyTypeOrbitName> EnemyTypesOrbitNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxMultiplier: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 10 in Jupiter.<br/>
		/// </remarks>
		int MaxMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllDriveMultiplier: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 1.0 in Jupiter.<br/>
		/// </remarks>
		float AllDriveMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
