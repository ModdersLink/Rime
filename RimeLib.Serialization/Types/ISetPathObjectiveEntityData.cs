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
	/// SetPathObjectiveEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISetPathObjectiveEntityData :
		IEntityData
	{
		/// <remarks>
		/// Objective: 'PathMovementObjectiveType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		PathMovementObjectiveType Objective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathSettings: 'PathObjectiveBehaviorSettings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPathObjectiveBehaviorSettings? PathSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearAllPathObjectives: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ClearAllPathObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
