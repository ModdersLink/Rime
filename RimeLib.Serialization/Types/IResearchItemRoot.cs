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
	/// ResearchItemRoot, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IResearchItemRoot :
		IResearchItemBase
	{
		/// <remarks>
		/// NumLevelsUnlocked: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int NumLevelsUnlocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubItems: 'ResearchItemList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IResearchItemList? SubItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
